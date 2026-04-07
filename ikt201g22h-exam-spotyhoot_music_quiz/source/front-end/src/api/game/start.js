export default async function startGame(host,gameCode){
    const url = `https://localhost:7238/api/game/${gameCode}/round/next/`;
    const result = await fetch(url, {
        method:"GET",
        headers:{
            'Content-Type':'application/json',
            'Authorization':host.code
        }
    })
    return result;
}