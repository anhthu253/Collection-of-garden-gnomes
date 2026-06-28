import "./GnomeForm.css"
import type { GnomeDto } from "../../dtos/GnomeDto";
import TextField from '@mui/material/TextField';
import Select from '@mui/material/Select';
import MenuItem from '@mui/material/MenuItem';
import type { GroupDto } from "../../dtos/GroupDto";

type Props = {
  gnome: GnomeDto;
  groups:GroupDto[];
  onChange: (key: string, value: any) => void;
};

export const GnomeForm =({ gnome, groups, onChange }: Props) => {
    
    const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
      const file = e.target.files?.[0];
      if (!file) return;

      const reader = new FileReader();

      reader.onload = () => {
          onChange("photo", reader.result as string); // base64 string
      };

      reader.readAsDataURL(file);
    };

   const toInputDate = (inputDate: Date | string | null) => {
        if (!inputDate) return "";

        const d = new Date(inputDate);

        if (isNaN(d.getTime())) return "";

        return d.toISOString().split("T")[0];
    };

  return (
    <div className="form-container">
      
      <TextField  id="outlined-multiline-static" label="Name" value={gnome.name} onChange={(e) => onChange("name", e.target.value)}/>
    
      <TextField
        id="outlined-multiline-static"
        type="number"
        label="Size"
        value={gnome.size}
        onChange={(e) => onChange("size", Number(e.target.value))}
      />

      <TextField
        id="outlined-multiline-static"
        type="number"
        label="Weight"
        value={gnome.weight}
        onChange={(e) => onChange("weight", Number(e.target.value))}
      />

      {/* Gender */}
      <select
        value={gnome.gender}
        onChange={(e) => onChange("gender", e.target.value)}
      >
        <option  value=""></option>
        <option  value="Male">Male</option>
        <option  value="Female">Female</option>
        <option  value="Other">Other</option>
      </select>

      {/* Hat Color */}
      <TextField
        id="outlined-multiline-static"
        label="Hat Color"
        value={gnome.hatColor}
        onChange={(e) => onChange("hatColor", e.target.value)}
      />

      {/* Price */}
      <TextField
        id="outlined-multiline-static"
        type="number"
        label="Price"
        value={gnome.price}
        onChange={(e) => onChange("price", Number(e.target.value))}
      />

      {/* Date */}
      <TextField
        id="outlined-multiline-static"
        type="date"
        label="Date of Purchase"
        value={toInputDate(gnome.dateOfPurchase)}
        onChange={(e) => onChange("dateOfPurchase", e.target.value)}
      />

      {/* Comment */}
      <TextField
        id="outlined-multiline-static"
        multiline
        label="Comment"
        value={gnome.comment}
        onChange={(e) => onChange("comment", e.target.value)}
      />

      <input
        type="file"
        onChange={handleFileChange}
      />

      {gnome.photo && (
        <img src={gnome.photo} alt="gnome" style={{ width: 120 }} />
      )}

      <Select
        multiple
        value={gnome.groupIds}
        onChange={(e) => onChange("groupIds", e.target.value as string[])}
    >
        {groups.map(group => (
            <MenuItem
                key={group.id}
                value={group.id}
            >
                {group.name}
            </MenuItem>
        ))}
    </Select>
    </div>
  );
}