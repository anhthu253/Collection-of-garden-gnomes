import { createSlice } from "@reduxjs/toolkit";
import {
  createGnome,
  deleteGnome,
  fetchAllGnomes,
  fetchGnome,
  updateGnome,
} from "./action";
import { InitialGnomeDto } from "../dtos/GnomeDto";

export const gnomeSlice = createSlice({
  name: "gnomes",
  initialState: {
    isGnomeListLoading: false,
    gnomes: [InitialGnomeDto],
    isGnomeLoading: false,
    gnome: InitialGnomeDto,
    error: "",
  },
  reducers: {
    cleanErrors: (state) => {
      state.error = "";
    },
  },
  extraReducers: (builder) => {
    builder.addCase(fetchAllGnomes.pending, (state) => {
      state.isGnomeListLoading = true;
    });
    builder.addCase(fetchAllGnomes.fulfilled, (state, action) => {
      state.isGnomeListLoading = false;
      state.gnomes = action.payload;
    });
    builder.addCase(fetchAllGnomes.rejected, (state) => {
      state.isGnomeListLoading = false;
    });
    builder.addCase(fetchGnome.pending, (state) => {
      state.isGnomeLoading = true;
    });
    builder.addCase(fetchGnome.fulfilled, (state, action) => {
      state.isGnomeLoading = false;
      state.gnome = action.payload;
    });
    builder.addCase(createGnome.fulfilled, (state, action) => {
      state.gnomes.push(action.payload);
    });
    builder.addCase(createGnome.rejected, (state, action) => {
      state.error = action.payload.errors.join("\n");
    });
    builder.addCase(updateGnome.fulfilled, (state, action) => {
      state.gnomes = state.gnomes.map((g) =>
        g.id === action.payload.id ? action.payload : g,
      );
    });
    builder.addCase(updateGnome.rejected, (state, action) => {
      state.error = action.payload.errors.join("\n");
    });
    builder.addCase(deleteGnome.fulfilled, (state, action) => {
      state.gnomes = state.gnomes.filter((g) => g.id !== action.payload);
    });
  },
});
export const { cleanErrors } = gnomeSlice.actions;
export default gnomeSlice.reducer;
