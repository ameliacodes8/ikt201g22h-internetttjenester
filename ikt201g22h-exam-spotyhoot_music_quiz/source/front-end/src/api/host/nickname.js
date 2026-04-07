export default async function setNickname(host){
    const url = `https://localhost:7238/api/user/${host.id}/nickname`;
    const result = await fetch(url, {
        method:"POST",
        headers:{
            'Content-Type':'application/json',
            'Authorization':host.code,
        },
        body:JSON.stringify({
            'nickname':host.nickname,
            'code':host.code,
        })
    })
    return result;
}