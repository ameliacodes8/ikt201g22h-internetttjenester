export default async function login(code) {
    const url = 'https://localhost:7238/api/user/login';
    const result = await fetch(url, {
        method:"POST",
        headers:{
            'Content-Type':'application/json',
        },
        body:JSON.stringify({'code':code})
    })
    .then(response => response.json());
    return result;
}