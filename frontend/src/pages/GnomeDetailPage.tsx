import "./GnomeDetailPage.css"
import { useEffect, useState } from "react";
import { useDispatch, useSelector } from "react-redux";
import { createGnome, fetchAllGroups, fetchGnome, updateGnome } from "../store/action";
import { useNavigate, useParams } from "react-router-dom";
import { InitialGnomeDto, type GnomeDto } from "../dtos/GnomeDto";
import type { RootState } from "../store";
import CircularProgress from "@mui/material/CircularProgress";
import { GnomeForm } from "../components/gnomes/GnomeForm";
import type { GroupDto } from "../dtos/GroupDto";
import { cleanErrors } from "../store/gnomeSlice.ts";

export const GnomeDetailPage = () => {
  const { id } = useParams();
  const navigate = useNavigate()
  const dispatch = useDispatch();
  const gnome = useSelector<RootState, GnomeDto>((state: any) => state.gnomes.gnome);
  const groups = useSelector<RootState, GroupDto[]>((state: any) => state.groups.groups);
  const isLoading = useSelector<RootState, boolean>((state: any) => state.gnomes.isGnomeLoading);
  const [form, setForm] = useState<GnomeDto>(InitialGnomeDto);
  const error = useSelector<RootState,string>(state => state.gnomes.error);

  useEffect(() => {
    if (id && id !== "new") dispatch(fetchGnome(id));
     return () => {
      dispatch(cleanErrors());
    };
  }, [dispatch, id]);

  useEffect(() => {
    dispatch(fetchAllGroups())
  }, [dispatch]);

  useEffect(() => {
    setForm(gnome);
  }, [gnome]);


  if (isLoading) return <CircularProgress />;

  const onChange = (key: string, value: any) => {
    setForm({ ...form, [key]: value });
  };

  const onSave = async () => {
    const payload = {
        ...form,
        dateOfPurchase: form.dateOfPurchase
          ? new Date(form.dateOfPurchase).toISOString()
          : null,
      };
    try {
      await dispatch(updateGnome({id, gnome:payload})).unwrap();
      navigate("/");
    }
    catch(err){
      // DO NOT navigate
    }
    
  };

  const onCreate = async () => {
    const {id,...postForm} = form
    const payload = {
        ...postForm,
        dateOfPurchase: postForm.dateOfPurchase
          ? new Date(postForm.dateOfPurchase).toISOString()
          : null,
    }
    try{
      await dispatch(createGnome(payload)).unwrap();
      navigate("/");
    }
    catch(err){
      //Do not navigate
    }
    
  };


  return (
    <div className="page-container">
      <h2>Edit Gnome</h2>

      <GnomeForm gnome={form} groups={groups} onChange={onChange} />
      {error.split("\n").map(line => <div style={{color:"red"}}>{line}</div>)}

      {/* ACTIONS */}
      <div className="action-container">
        {id && id !== "new" && <button onClick={onSave}>Save</button>}
        {id === "new" && <button onClick={onCreate}>Create</button>}
        <button onClick={() => navigate("/")}>Cancel</button>
      </div>
    </div>
  )
}