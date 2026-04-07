import { useNavigate } from "react-router"

export default function LaunchButton () {
    const navigate = useNavigate();
    
    const handleClick = () => {
        navigate('/nickname');
    }
    return <button class="btn btn-success me-3" onClick={handleClick}>Launch</button>
}