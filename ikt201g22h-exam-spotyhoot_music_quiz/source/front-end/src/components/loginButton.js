import { useNavigate } from "react-router";
import deleteHost from "../api/host/delete";
import authenticate from "../api/spotify/login"
import Store from "../util/store";

function LoginButton() {
    const clickHandler = async () => {
        authenticate();
    }
    return (
        <button class="btn btn-primary"  onClick={clickHandler}>Login</button>
    )
}

function LogoutButton(){
    const navigate = useNavigate();
    const clickHandler = async () => {
        await deleteHost(Store.getHost());
        Store.clearHost();
        navigate('/');
    }
    return (
        <button class="btn btn-danger" onClick={clickHandler}>Log out</button>
    )
}

export {LoginButton, LogoutButton}