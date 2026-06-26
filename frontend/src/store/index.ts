import { configureStore } from "@reduxjs/toolkit";
import gnomeReducer from "./gnomeSlice";
import groupReducer from "./groupSlice";

export const store = configureStore({
  reducer: {
    gnomes: gnomeReducer,
    groups: groupReducer,
  },
});
export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
