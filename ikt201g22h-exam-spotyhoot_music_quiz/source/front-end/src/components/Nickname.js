import { useNavigate } from "react-router";
import setNickname from "../api/host/nickname";
import Store from "../util/store";

export default function Nickname(){
    const navigate = useNavigate();
    const handleSubmit = async (event) => {
        event.preventDefault();
        const host = Store.getHost();
        host.nickname = event.target.nickname.value
        Store.setHost(host);
        await setNickname(host);
        navigate('/playlist')
    }
    return(
        <form onSubmit={handleSubmit}>
            <div class="row">
                <div class="col-md-5">
                    <input class="form-control" type="text" placeholder="Nickname" name="nickname" />
                </div>
                <div class="col-md-2">
                    <button className="btn btn-primary" type="submit">Save</button>
                </div>
            </div>
        </form>
    )
}