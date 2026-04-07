import './App.css';
import { BrowserRouter, Routes, Route, Navigate, Outlet} from "react-router-dom"
import Home from './components/Home';
import Game from './components/Game';
import PlaylistSelect from './components/PlaylistSelect';
import Layout from './Layout'
import SpotifyCallback from './components/spotifyCallback';
import Nickname from './components/Nickname';
import HostHome from './components/HostHome';
import Store from './util/store';

function AuthenticateHost(){
  return  Store.ishost() ? (
    <Outlet/>
    ) : (
    <Navigate to="/"/>
    )
}

function AuthenticatePlayer(){
  return  Store.ishost() || Store.isPlayer() ? (
    <Outlet/>
    ) : (
    <Navigate to="/"/>
    )
}

function App() {

  return (
    <div className="App">
      <BrowserRouter>
        <Routes>
          <Route path="/" layout={Layout} element={<Home/>} />
          <Route path='/callback/' element={<SpotifyCallback />} />
          <Route element={<AuthenticatePlayer/>}>
            <Route path="/game/:code" layout={Layout} element={<Game/>}  />
            <Route element={<AuthenticateHost/>}>
              <Route path="/dashboard" layout={Layout} element={<HostHome/>} />
              <Route path="/nickname" layout={Layout} element={<Nickname/>}  />
              <Route path="/playlist" layout={Layout} element={<PlaylistSelect/>}  />
            </Route>
          </Route>
        </Routes>
      </BrowserRouter>
    </div>
  );

}

export default App;
