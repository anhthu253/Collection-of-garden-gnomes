import { createSlice } from "@reduxjs/toolkit";
import { fetchAllGroups } from "./action";
import { InitialGroupDto } from "../dtos/GroupDto";

export const groupSlice = createSlice({
  name: "groups",
  initialState: {
    isLoading: false,
    groups: [InitialGroupDto],
    group: InitialGroupDto,
  },
  reducers: {},
  extraReducers: (builder) => {
    builder.addCase(fetchAllGroups.pending, (state) => {
      state.isLoading = true;
    });
    builder.addCase(fetchAllGroups.fulfilled, (state, action) => {
      state.isLoading = false;
      state.groups = action.payload;
    });
  },
});
export default groupSlice.reducer;
