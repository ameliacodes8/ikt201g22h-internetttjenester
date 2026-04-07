import { HubConnectionBuilder } from '@microsoft/signalr';

export default function connect(){
    return new HubConnectionBuilder()
    .withUrl('https://localhost:7238/gameHub')
    .withAutomaticReconnect()
    .build();
}