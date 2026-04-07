import Store from "../../util/store";

export default async function launchGame(host, playlist){
    const url = 'https://localhost:7238/api/game/launch';
    const result = await fetch(url, {
        method:"POST",
        headers:{
            'Content-Type':'application/json',
            'Authorization':host.code
        },
        body:JSON.stringify(
            {
                hostId:host.id,
                playlistId:playlist,
            })
    })
    .then(response => response.json());
    return result;
}