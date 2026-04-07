const Store = {
    setHost: (host) => {sessionStorage.setItem("spyht.user.host",JSON.stringify(host));},
    getHost: () => {return JSON.parse(sessionStorage.getItem("spyht.user.host"))},
    ishost: () => { return !(Store.getHost() === null);},
    clearHost: () => {sessionStorage.removeItem("spyht.user.host")},

    setNickname: (nickname) => {sessionStorage.setItem("spyht.user.nickname",nickname);},
    getNickname: () => {return sessionStorage.getItem("spyht.user.nickname")},

    setGame: (game) => {sessionStorage.setItem("spyht.game",JSON.stringify(game));},
    getGame: () => {return JSON.parse(sessionStorage.getItem("spyht.game"));},
    clearGame: () => {sessionStorage.removeItem("spyht.game")},

    setPlayer: (player) => {sessionStorage.setItem("spyht.user.player",JSON.stringify(player))},
    getPlayer: () => {return JSON.parse(sessionStorage.getItem("spyht.user.player"))},
    isPlayer: () => {return !(Store.getPlayer ===null)},
    clearPlayer: () => {sessionStorage.removeItem("spyht.user.player")},

    setDevice: (device) => {sessionStorage.setItem("spyht.user.device",device)},
    getDevice: () => { return sessionStorage.getItem("spyht.user.device")},
    clearDevice: () => {sessionStorage.removeItem("spyht.user.device")},

}
export default Store