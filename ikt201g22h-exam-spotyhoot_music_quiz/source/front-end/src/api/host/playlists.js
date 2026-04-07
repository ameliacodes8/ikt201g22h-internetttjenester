export default async function getPlaylists(host) {
    const url = `https://localhost:7238/api/user/${host.id}/playlist`;
    const result = await fetch(url, {
        method:"GET",
        headers:{
            'Content-Type':'application/json',
            'Authorization':host.code
        },
    })
    .then(response => response.json());
    return result;
}