import {LogoutButton} from './loginButton';
import LaunchButton from './LaunchButton';
import Store from '../util/store';
import JoinGame from './JoinGame';

export default function HostHome () {
  return (
    <div>
      <h1>Join a game: </h1>
      <JoinGame/>
      <h1>Or</h1> 
      <LaunchButton/>  
      <LogoutButton/>
    </div>  
  )}
