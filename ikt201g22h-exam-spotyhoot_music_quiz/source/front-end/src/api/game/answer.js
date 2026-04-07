export default async function sendAnswer(gameCode,playerId, answer){
    const url = `https://localhost:7238/api/game/${gameCode}/answer/`;
    const result = await fetch(url, {
        method:"POST",
        headers:{
            'Content-Type':'application/json'
        },
        body:JSON.stringify(
            {
                playerId:playerId,
                playerAnswer:answer,
            })
    })
    return result;
}