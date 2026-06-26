import { useNavigate } from "react-router-dom";
import type { GnomeDto } from "../../dtos/GnomeDto";
import { useDispatch } from "react-redux";
import { deleteGnome } from "../../store/action";

export const GnomeGridView = ({ gnomes }: { gnomes: GnomeDto[] }) => {
    const navigate = useNavigate();
    const dispatch = useDispatch();
    const create = ()=>{

    }
    return (
        <div className="gnome-grid">
        {gnomes.map(g => (
            <div key={g.id}>
            <img src={g.photo} className="gnome-photo" />
            <p>{g.name}</p>
            </div>
        ))}
        <button onClick={() => navigate(`/gnomes/${g.id}`)}>
                    Details
        </button>
        
        <button onClick={() => dispatch(deleteGnome(g.id))}>
            Delete
        </button>
        </div>
    );

}