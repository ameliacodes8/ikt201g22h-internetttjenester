import { useNavigate } from "react-router";
import joinGame from "../api/game/join";
import Store from "../util/store";

export default function JoinGame(){
    
    const navigate = useNavigate();
    const handleSubmit = async (e) => {
        e.preventDefault();
        const { target } = e;
        const player = await joinGame(target.nickname.value, target.game.value);
        Store.setPlayer(player);
        navigate(`/game/${target.game.value}`)
        
    }
    return(
        <form onSubmit={handleSubmit}>

                <input class="form-control text-center" type="text" placeholder="GameCode" name="game" />

                <input class="form-control text-center" type="text" placeholder="Nickname" name="nickname" />

                <button class="btn btn-primary mt-3 mb-5" type="submit">Join</button>


        </form>
    );
}