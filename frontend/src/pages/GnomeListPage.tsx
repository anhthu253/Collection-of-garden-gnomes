import { useSelector } from "react-redux"
import type { RootState } from "../store";
import type { GnomeDto } from "../dtos/GnomeDto";
import { useEffect, useMemo, useState } from "react";
import { useDispatch } from 'react-redux';
import { fetchAllGnomes } from "../store/action";
import CircularProgress from '@mui/material/CircularProgress';
import { GnomeListView } from "../components/gnomes/GnomeListView";
import { GnomeGridView } from "../components/gnomes/GnomeGridView";

export const GnomeListPage = () => {
  const dispatch = useDispatch();
  const gnomes = useSelector<RootState, GnomeDto[]>((state: any) => state.gnomes.gnomes);
  const isLoading = useSelector<RootState, boolean>((state: any) => state.gnomes.isGnomeListLoading);
  const [view, setView] = useState<"list" | "grid">("list");
  const [filter, setFilter] = useState<string>("");

const filteredGnomes = useMemo(() => {
  return gnomes.filter((g) =>
    g.name.toLowerCase().includes(filter.toLowerCase())
  );
}, [gnomes, filter]);

  useEffect(() => {
    dispatch(fetchAllGnomes());
  }, []);
  if (isLoading) return <CircularProgress />;
    
  
  return (
    <div>
      <input
        value={filter}
        onChange={(e) => setFilter(e.target.value)}
        placeholder="Search..."
      />
      <div>
        <button onClick={() => setView("list")}>List</button>
        <button onClick={() => setView("grid")}>Grid</button>
      </div>
      
      <div>{view === "list" ? <GnomeListView gnomes={filteredGnomes} /> : <GnomeGridView gnomes={filteredGnomes}/>}</div>
    </div>
  )
}
