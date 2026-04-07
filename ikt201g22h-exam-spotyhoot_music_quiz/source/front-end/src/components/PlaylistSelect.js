import React, { useRef } from 'react';
import {useEffect, useState} from 'react';
import getPlaylists from '../api/host/playlists';
import Store from '../util/store';
import PlayButton from './PlayButton';

function PlaylistSelect(){
    const [playlists, setPlaylists] = useState([])
    const didLoadPlaylist = useRef(false);
  
    useEffect(() => {
        if(didLoadPlaylist.current === false ){
          const fetchData = async () => {
            const data = await getPlaylists(Store.getHost());
      
          // set state with the result
          setPlaylists(data)
        }
      
        // call the function
        fetchData()
          // make sure to catch any error
          .catch(console.error);;
        }

      }, [])

      const renderPlaylists = () => {
        return playlists.map(playlist => (
          <div class="row" key={playlist.id}>
            <div class="col">
              <div class="playlist">{playlist.name}</div>
            </div>
            <div class="col">
              <PlayButton playlistId={playlist.id}/>
            </div>
          </div>
        ))
      }


    return(
        <div className='app'>
            <h1>
                Playlists
            </h1>
              {renderPlaylists()}
            
        </div>
    );
}
export default PlaylistSelect;