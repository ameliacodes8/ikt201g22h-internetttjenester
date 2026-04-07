export default async function getPlayers(gameCode){
    const url = `https://localhost:7238/api/game/${gameCode}/player`;
    const result = await fetch(url, {
        method:"GET",
        headers:{
            'Content-Type':'application/json'
        },
    })
    .then(response => response.json());
    return result;
}