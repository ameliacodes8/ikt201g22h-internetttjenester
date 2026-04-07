import sendAnswer from "../api/game/answer";
import Store from "../util/store"

export default function AnswerButton(props){
    const { callback } = props;
    const handleClick = async(callback)=>{
        let id;
        if (!Store.ishost()){
            const player = Store.getPlayer();
            id = player.id;
        } else {
            const host = Store.getHost();
            id = host.id;
        }
        sendAnswer(props.game, id, props.option);
        callback();

    }
    return <button className="btn btn-primary btn-answer" onClick={() => {handleClick(callback)}}>{props.option}</button>
}