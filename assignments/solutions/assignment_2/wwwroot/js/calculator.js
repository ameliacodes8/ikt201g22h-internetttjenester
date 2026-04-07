const numberButtons = document.querySelectorAll(".number-button")
const operationButtons = document.querySelectorAll(".operation-button")
const displayElement = document.querySelector("#display")
const resetButton = document.querySelector("#reset")
const clearButton = document.querySelector("#clear")
const equalsButton = document.querySelector("#equals")
const regex = /([0-9]+)+/g
let operationClicked = false

function appendNumber(number) {
    displayElement.innerText += number
}

function appendOperation(operation) {
    operationClicked = true

    const lastEntry = displayElement.innerText.slice(-1);
    if (lastEntry === "" || lastEntry === "+" || lastEntry === "-" || lastEntry === "*" || lastEntry === "/") {
        displayElement.innerText = displayElement.innerText.slice(0, -1) + operation
        return
    }

    displayElement.innerText += operation
}

equalsButton.addEventListener("click", function () {
    const result = eval(displayElement.innerText)

    if (isNaN(parseInt(result))) {
        displayElement.innerText = ""
    } else {
        displayElement.innerText = eval(displayElement.innerText)
    }
})

clearButton.addEventListener("click", function () {
    if (!operationClicked) {
        displayElement.innerText = ""
        operationClicked = false
    }

    const lastEntry = displayElement.innerText.slice(-1);
    if (lastEntry === "" || lastEntry === "+" || lastEntry === "-" || lastEntry === "*" || lastEntry === "/") {
        return
    }

    const numbers = displayElement.innerText.match(regex)
    const remove = numbers[numbers.length-1].length
    displayElement.innerText = displayElement.innerText.slice(0, -parseInt(remove))
})

resetButton.addEventListener("click", function () {
    displayElement.innerText = ""
    operationClicked = false
})

numberButtons.forEach(function (button) {
    button.addEventListener("click", function (event) {
        const clickedNumber = event.target.innerText
        appendNumber(clickedNumber)
    })
})

operationButtons.forEach(function (button) {
    button.addEventListener("click", function (event) {
        const clickedOperation = event.target.innerText
        appendOperation(clickedOperation)
    })
})