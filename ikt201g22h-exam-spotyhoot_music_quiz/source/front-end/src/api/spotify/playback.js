import { useEffect, useRef, useState } from "react";
import Store from "../../util/store";
import setDevice from "../host/device";

function WebPlayback(props) {
    const didPlayerLoad = useRef(false);
    useEffect(() => {
        if(didPlayerLoad.current === false){
            didPlayerLoad.current = true;
            const script = document.createElement("script");
            script.src = "https://sdk.scdn.co/spotify-player.js";
            script.async = true;
        
            document.body.appendChild(script);
        
            window.onSpotifyWebPlaybackSDKReady = () => {
        
                const player = new window.Spotify.Player({
                    name: 'Web Playback SDK',
                    getOAuthToken: cb => { cb(props.token); },
                    volume: 0.5
                });
        
                player.addListener('ready', ({ device_id }) => {
                    Store.setDevice(device_id);
                    setDevice(Store.getHost(),device_id);
                });
        
                player.addListener('not_ready', ({ device_id }) => {
                    console.log('Device ID has gone offline', device_id);
                });
        
        
                player.connect();
        
            };
        }

    }, []);
    
    return (
       <>
         <div className="container">
            <div className="main-wrapper">
 
             </div>
         </div>
       </>
     );
 }
 
 export default WebPlayback