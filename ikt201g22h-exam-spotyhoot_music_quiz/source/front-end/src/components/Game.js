import Store from "../util/store";
import { useEffect, useRef, useState } from "react";
import { HubConnectionBuilder } from "@microsoft/signalr";
import getPlayers from "../api/game/players";
import { useNavigate, useParams } from "react-router";
import {StartButton,EndButton} from "./StartButton";
import AnswerButton from "./AnswerButton";
import WebPlayback from "../api/spotify/playback";
import getRandomArray from "../util/answerOrder";


function Game(){
    const [players, setPlayers] = useState([]);
    const [options, setOptions] = useState(null);
    const [scores, setScores] = useState(null);
    const [time, setTime] = useState(undefined);
    const [index, setIndex] = useState([]);
    const didHubConnect = useRef(false);
    const { code } = useParams();
    const host = Store.getHost();
    const navigate = useNavigate();


    useEffect(() => {
        if(didHubConnect.current === false){
            didHubConnect.current = true;
            const connection = new HubConnectionBuilder()
            .withUrl('https://localhost:7238/gameHub')
            .withAutomaticReconnect()
            .build();
            connection.start()
            .then(result => {
                console.log('Connected!');
                connection.invoke('AddToGame',code);
                connection.on('ReceivePlayers', message => {
                    setPlayers(message);
                });
                connection.on('ReceiveOptions',message => {
                    setOptions(message);
                    setIndex(getRandomArray(4));
                });
                connection.on('ReceiveScores', message => {
                    setScores(message);
                    setOptions(null);
                    setTime(undefined);
                });
                connection.on('GameOver', () => {
                    const host = Store.getHost();
                    if(host){
                        Store.clearGame();
                        Store.clearDevice();
                    }
                    const player = Store.getPlayer();
                    if(player){
                        Store.clearPlayer();
                    }
                    navigate('/dashboard');
                });
                connection.on('ReceiveTime', message => {
                    setTime(message);
                })
            })
            .catch(e => console.log('Connection failed: ', e));

            const fetchData = async () => {
                const data = await getPlayers(code);
                setPlayers(data);
            }
            fetchData();
        }

    },[code,navigate])

    const handleClickAnswerCallback = () => {
        setOptions(null);
        setScores(null);
    }

    if( options ) {
        return(
            <div>
                {Store.ishost() && <WebPlayback token={host.token}/>}
                <h1 className="clock">{time}</h1>
                <div class="row">
                    <div class="col">
                        <AnswerButton option={options[index[0]]} game={code} callback={handleClickAnswerCallback}/>
                    </div>
                    <div class="col">
                        <AnswerButton option={options[index[1]]} game={code} callback={handleClickAnswerCallback}/>
                    </div>
                </div>
                <div class="row">
                <div class="col">
                        <AnswerButton option={options[index[2]]} game={code} callback={handleClickAnswerCallback}/>
                    </div>
                    <div class="col">
                        <AnswerButton option={options[index[3]]} game={code} callback={handleClickAnswerCallback}/>
                    </div>
                </div>
            </div>
        )
    } else {
        return(
            <div>
                {Store.ishost() && <WebPlayback token={host.token}/>}
                <h1 className="game-code">Game code: {code}</h1>
                {players.map((player)=>{return (
                    <h3 key={player.id}>
                        {player.nickname} 
                        {scores && <> score: {scores[player.nickname]}</>}
                    </h3>)
                })}
                {Store.ishost() ? <div className="game-control"><StartButton code={code}/><EndButton code={code}/></div> : <h2>Waiting for host...</h2>}
    
            </div>
        );
    }

}
export default Game;
