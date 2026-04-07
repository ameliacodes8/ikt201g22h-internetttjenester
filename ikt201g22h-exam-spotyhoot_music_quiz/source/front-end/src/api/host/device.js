export default async function setDevice(host, deviceId){
    const url = `https://localhost:7238/api/user/${host.id}/device/`;
    const result = await fetch(url, {
        method:"POST",
        headers:{
            'Content-Type':'application/json',
            'Authorization':host.code
        },
        body:JSON.stringify(
            {
                deviceId:deviceId,
            })
    })
    return result;
}