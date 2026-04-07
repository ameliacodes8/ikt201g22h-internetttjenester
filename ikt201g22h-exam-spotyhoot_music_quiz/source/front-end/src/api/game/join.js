export default async function joinGame(nickname,game){
    const url = `https://localhost:7238/api/game/${game}/join/`;
    const result = await fetch(url, {
        method:"POST",
        headers:{
            'Content-Type':'application/json'
        },
        body:JSON.stringify(
            {
                nickname:nickname
            })
    })
    .then(response => response.json());
    return result;
}