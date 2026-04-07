import {LoginButton} from './loginButton';
import JoinGame from './JoinGame';

const Home = () => {
  return (
    <div>
      <h1>Join a game: </h1>
      <JoinGame/>
      <h1>Or</h1>
        <LoginButton/>
    </div>  
  )
  }
  export default Home