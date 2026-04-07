export default async function deleteHost(host){
    const url = `https://localhost:7238/api/user/${host.id}`;
    const result = await fetch(url, {
        method:"DELETE",
        headers:{
            'Content-Type':'application/json',
            'Authorization':host.code
        },
    })
    return result;
}