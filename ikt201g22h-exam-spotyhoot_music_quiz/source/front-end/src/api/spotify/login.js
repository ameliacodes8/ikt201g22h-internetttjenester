export default function authenticate() {
    const client_id = "1f70a3e86f7b4d9496f942466484d010";
    const redirect_uri = 'http://localhost:3000/callback';
    const scope = 'playlist-read-private user-modify-playback-state streaming user-read-email user-read-private user-read-playback-state'

    window.location = 'https://accounts.spotify.com/authorize?'+
        'response_type=code'+
        '&client_id='+client_id+
        '&scope='+scope+
        '&redirect_uri='+redirect_uri+
        '&state=213213123'+
        '&show_dialog=true'
    

}