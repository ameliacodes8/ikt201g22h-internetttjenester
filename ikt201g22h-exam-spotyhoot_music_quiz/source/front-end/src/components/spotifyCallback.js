import { useEffect, useRef, useState } from "react";
import { Navigate, useLocation } from "react-router";
import login from "../api/host/login";
import Store from "../util/store";

export default function SpotifyCallback(){
    const search = useLocation().search;
    const code = new URLSearchParams(search).get('code');
    const state = new URLSearchParams(search).get('state');
    const error = new URLSearchParams(search).get('error');
    const didUserLogin = useRef(false);
    const [hasLoaded, setHasLoaded] = useState(false);

    useEffect(() => {
        if( didUserLogin.current === false )
        {
            didUserLogin.current = true;
            const hostData = async () => {
                if ( code ) {
                    const user = await login(code)
                    Store.setHost(user);
                    setHasLoaded(true);
                }
            }
            hostData();

        }


    },[])


    
    return hasLoaded ?  <Navigate to="/dashboard"/> : <p>Loading...</p>
    
}