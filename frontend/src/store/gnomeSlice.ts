import { createSlice } from "@reduxjs/toolkit";
import { deleteGnome, fetchAllGnomes, fetchGnome, updateGnome } from "./action";
import { InitialGnomeDto } from "../dtos/GnomeDto";

export const gnomeSlice = createSlice({
  name: "gnomes",
  initialState: {
    isGnomeListLoading: false,
    gnomes: [InitialGnomeDto],
    isGnomeLoading: false,
    gnome: InitialGnomeDto,
  },
  reducers: {},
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
    builder.addCase(updateGnome.fulfilled, (state, action) => {
      state.gnomes = state.gnomes.map((g) =>
        g.id === action.payload.id ? action.payload : g,
      );
    });
    builder.addCase(deleteGnome.fulfilled, (state, action) => {
      state.gnomes = state.gnomes.filter((g) => g.id !== action.payload);
    });
  },
});
export default gnomeSlice.reducer;
