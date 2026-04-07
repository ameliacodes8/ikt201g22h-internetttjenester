import { useNavigate } from "react-router"
import joinGame from "../api/game/join";
import launchGame from "../api/game/launch"
import Store from "../util/store"

export default function PlayButton (props) {
    const navigate = useNavigate();
    const handleClick = async () => {
        const host = Store.getHost()
        const game = await launchGame(host,props.playlistId)
        //await joinGame(host.nickname,game.code);
        Store.setGame(game);
        navigate(`/game/${game.code}`);
    }
    return <button className="btn btn-primary" onClick={handleClick}>Play</button>
}