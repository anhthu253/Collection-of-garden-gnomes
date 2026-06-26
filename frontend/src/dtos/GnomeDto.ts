export type GnomeDto = {
  id: number;
  name: string;
  size: number;
  weight: number;
  gender: string;
  hatColor: string;
  photo: string;
  price: number;
  dateOfPurchase: Date | null;
  comment: string;
  groupIds: string[];
};

export const InitialGnomeDto: GnomeDto = {
  id: 0,
  name: "",
  size: 0,
  weight: 0,
  gender: "",
  hatColor: "",
  photo: "",
  price: 0,
  dateOfPurchase: null,
  comment: "",
  groupIds: [],
};
