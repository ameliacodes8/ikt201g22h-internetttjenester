import { useNavigate } from "react-router";
import endGame from "../api/game/end";
import startGame from "../api/game/start"
import device from "../api/spotify/playback";
import Store from "../util/store"

function StartButton (props){
    const handleClick = async () => {
        const host = Store.getHost();
        await startGame(host,props.code);
    }

    return (
        <button className="btn btn-success" onClick={handleClick}>Play</button>
    )
}

function EndButton(props){
    const handleClick = async () => {
        const host = Store.getHost();
        await endGame(host, props.code);
    }
    return <button className="btn btn-danger" onClick={handleClick}>End game</button>
}

export {StartButton, EndButton};