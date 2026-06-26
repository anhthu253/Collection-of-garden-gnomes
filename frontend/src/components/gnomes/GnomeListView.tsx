import "./GnomeListView.css";
import { useNavigate } from "react-router-dom";
import type { GnomeDto } from "../../dtos/GnomeDto"
import { useDispatch } from 'react-redux';
import { deleteGnome } from "../../store/action";

export const GnomeListView = ({ gnomes }: { gnomes: GnomeDto[] }) => {
    const navigate = useNavigate();
    const dispatch = useDispatch();
    const totalPrice = gnomes.reduce((sum, g) => sum + g.price,0);
    return (
        <div>
        <div>Total Price: {totalPrice}</div>
        <div>Number of Gnomes: {gnomes.length}</div>
        {gnomes.map(g => (
        <div key={g.id} className="gnome-row">
            <img src={g.photo} className="gnome-photo"/>
            <span>{g.name}</span>

            <button onClick={() => navigate(`/gnomes/${g.id}`)}>
            Details
            </button>

            <button onClick={() => dispatch(deleteGnome(g.id))}>
            Delete
            </button>
        </div>
        ))}
        <button onClick={() => navigate(`/gnomes/new`)}>New</button>
    </div>
  )
}