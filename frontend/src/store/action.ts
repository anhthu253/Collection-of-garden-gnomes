import { createAsyncThunk } from "@reduxjs/toolkit";
import axios from "axios";
import type { GnomeDto } from "../dtos/GnomeDto";
import type { ApiError } from "../types/ApiError";
const apiUrl = import.meta.env.VITE_API_URL;
const api = axios.create({
  baseURL: apiUrl,
  withCredentials: false,
  headers: { "Content-Type": "application/json" },
});
export const extractApiError = (e: unknown): ApiError => {
  if (axios.isAxiosError(e)) {
    const data = e.response?.data as any;
    return {
      message: data?.message || data?.title || e.message || "Server error",

      status: e.response?.status ?? 500,

      errors: Array.isArray(data?.errors) ? data.errors : undefined,
    };
  }
  return {
    message: "Unknown error",
    status: 500,
  };
};

export const fetchAllGnomes: any = createAsyncThunk(
  "gnomes/fetchAll",
  async (_, { rejectWithValue }: any) => {
    try {
      const response = await api.get("/gnomes");
      return response.data;
    } catch (e: any) {
      return rejectWithValue(extractApiError(e));
    }
  },
);

export const fetchGnome: any = createAsyncThunk(
  "gnomes/fetch",
  async (gnomeId: string, { rejectWithValue }: any) => {
    try {
      const response = await api.get(`/gnomes/${gnomeId}`);
      return response.data;
    } catch (e: any) {
      return rejectWithValue(extractApiError(e));
    }
  },
);

export const createGnome: any = createAsyncThunk(
  "gnomes/create",
  async (gnome: GnomeDto, { rejectWithValue }: any) => {
    try {
      const response = await api.post(`/gnomes`, gnome);
      return response.data;
    } catch (e: any) {
      return rejectWithValue(extractApiError(e));
    }
  },
);

export const updateGnome: any = createAsyncThunk(
  "gnomes/update",
  async (
    { id, gnome }: { id: string; gnome: GnomeDto },
    { rejectWithValue }: any,
  ) => {
    try {
      const response = await api.put(`/gnomes/${id}`, gnome);
      return response.data;
    } catch (e: any) {
      return rejectWithValue(extractApiError(e));
    }
  },
);

export const deleteGnome: any = createAsyncThunk(
  "gnomes/delete",
  async (gnomeId: string, { rejectWithValue }: any) => {
    try {
      const response = await api.delete(`/gnomes/${gnomeId}`);
      return response.data;
    } catch (e: any) {
      const error = {
        message: e.response?.data?.message || "General server error",
        status: e.response?.data?.code || 500,
      };
      return rejectWithValue(error);
    }
  },
);

export const fetchAllGroups: any = createAsyncThunk(
  "groups/fetchAll",
  async (_, { rejectWithValue }: any) => {
    try {
      const response = await api.get("/groups");
      return response.data;
    } catch (e: any) {
      const error = {
        message: e.response?.data?.message || "General server error",
        status: e.response?.data?.code || 500,
      };
      return rejectWithValue(error);
    }
  },
);
