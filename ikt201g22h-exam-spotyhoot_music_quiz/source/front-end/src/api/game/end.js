export default async function endGame(host,gameCode){
    const url = `https://localhost:7238/api/game/${gameCode}/end/`;
    const result = await fetch(url, {
        method:"GET",
        headers:{
            'Content-Type':'application/json',
            'Authorization':host.code
        }
    })
    return result;
}