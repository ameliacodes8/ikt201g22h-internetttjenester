import os
import time
from contextlib import contextmanager, suppress

import docker
import faker
import inflection
import pytest
import requests
from pathlib import Path
from selenium import webdriver
from selenium.webdriver.common.by import By
from selenium.webdriver.support.expected_conditions import staleness_of
from selenium.webdriver.support.ui import WebDriverWait


@pytest.fixture()
def fake():
    return faker.Faker()


@pytest.fixture()
def app(request):
    selenium = None
    selenium_ip = None
    selenium_image = None

    solution = None
    solution_ip = None
    solution_image = None

    driver = None

    assert 'SELENIUM_IMAGE' in os.environ, 'SELENIUM_IMAGE not set. Required.'
    selenium_image = os.environ['SELENIUM_IMAGE']

    assert 'SOLUTION_IMAGE' in os.environ, 'SOLUTION_IMAGE not set. Required.'
    solution_image = os.environ['SOLUTION_IMAGE']

    container_timeout = os.environ['CONTAINER_TIMEOUT'] if 'CONTAINER_TIMEOUT' in os.environ else 30
    page_load_timeout = os.environ['PAGE_LOAD_TIMEOUT'] if 'PAGE_LOAD_TIMEOUT' in os.environ else 10
    element_timeout = os.environ['ELEMENT_TIMEOUT'] if 'ELEMENT_TIMEOUT' in os.environ else 5

    try:
        # Start containers
        selenium, selenium_ip = start_container(selenium_image, 4444, 'Selenium Grid', container_timeout)
        selenium_url = f'http://{ selenium_ip }:4444/wd/hub'

        solution, solution_ip = start_container(solution_image, 80, 'bootstrap', container_timeout)
        solution_url = f'http://{solution_ip}'

        # Connect to Selenium
        driver = webdriver.Remote(command_executor=selenium_url, options=webdriver.ChromeOptions())
        assert driver, f'Failed to connect to Selenium. URL: { selenium_url }'

        driver.set_page_load_timeout(page_load_timeout)
        driver.implicitly_wait(element_timeout)
        driver.set_window_size(1920, 1080)

        yield App(driver, solution_url, page_load_timeout, element_timeout)
    finally:
        if driver:
            with suppress(Exception):
                driver.save_screenshot(f'/results/screenshots/{request.node.name}.png')

            driver.quit()

        if selenium:
            with suppress(Exception):
                selenium.remove(force=True)

        if solution:
            with suppress(Exception):
                print(solution.logs().decode('utf-8'))

            with suppress(Exception):
                solution.remove(force=True)


class App:
    def __init__(self, driver: webdriver.Chrome, dotnet_url, page_load_timeout, element_timeout):
        self.driver = driver
        self.dotnet_url = dotnet_url
        self._page_load_timeout = page_load_timeout
        self._element_timeout = element_timeout

    @contextmanager
    def wait(self, timeout=None):
        timeout = timeout if timeout else self._page_load_timeout
        old_page = self.driver.find_element(By.TAG_NAME, 'html')
        yield
        try:
            WebDriverWait(self.driver, timeout).until(staleness_of(old_page))
        except Exception as e:
            pytest.fail('Page failed to refresh when it was expected to. Check screenshots for clues.')

        self.driver.implicitly_wait(0)
        error = self.find('.error-code')
        self.driver.implicitly_wait(self._element_timeout)
        assert not error, f'Request failed with a network error: { error[0].text }'

    def get(self, url=''):
        url = f'{ self.dotnet_url }/{ url }'
        success = False

        # Retry 3 times
        for _ in range(3):
            try:
                with self.wait(self._page_load_timeout):
                    self.driver.get(url)

                success = True
                break
            except Exception:
                print('Page failed to load, retrying...')

        assert success, f'Failed to load page. Slow response? URL: { url }'

        return self.driver

    def find(self, what, page=False):
        if type(what) is list:
            if not page:
                what = [f'main { w }' for w in what]
            search = ', '.join(what)
        else:
            search = what if page else f'main { what }'

        elements = self.driver.find_elements(By.CSS_SELECTOR, search)

        return elements

    def find_ids(self, ids, required=True, obj=False):
        search = [f'#{id_}' for id_ in ids]
        elements = self.driver.find_elements(By.CSS_SELECTOR, ', '.join(search))

        if required:
            have_ids = {e.get_attribute('id') for e in elements}
            missing_ids = set(ids) - have_ids

            assert not missing_ids, 'One or more of the UI element IDs are missing: %s' % ', '.join(missing_ids)

        if obj:
            for id_ in ids:
                attr = id_.replace('Input_', '')
                attr = inflection.underscore(attr)
                setattr(obj, attr, self.one(elements, 'id', id_))

        return elements

    @staticmethod
    def read_file(path):
        return Path(path).read_text()

    @staticmethod
    def one(elements, attribute, value):
        return next(iter(App.all(elements, attribute, value)), None)

    @staticmethod
    def all(elements, attribute, value):
        return [e for e in elements if value in e.get_attribute(attribute).split()]


def start_container(image, port, needle, timeout):
    client = docker.from_env()

    container = client.containers.run(image, shm_size='2g', detach=True, init=True, auto_remove=True)
    container.reload()

    assert container, f'Failed to start { image } container.'

    ip = container.attrs['NetworkSettings']['IPAddress']

    assert wait_for_page_content(f'http://{ ip }:{ port }', timeout, needle), \
        f'Failed waiting for { image } container availability.'

    return container, ip


def wait_for_page_content(url, timeout, needle):
    start_time = time.time()
    while time.time() - start_time < timeout:
        try:
            res = requests.get(url, timeout=5)

            if needle in res.text:
                return True
        except Exception:
            time.sleep(1)

    return False
