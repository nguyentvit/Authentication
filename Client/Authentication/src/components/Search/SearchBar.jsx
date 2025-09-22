import { useState } from "react";
import { BiSearch } from "react-icons/bi";

export default function SearchBar({
  placeholder = "Tìm kiếm...",
  onSearch,
  className = "",
  inputClassName = "",
}) {
  const [query, setQuery] = useState("");

  const handleChange = (e) => {
    const value = e.target.value;
    setQuery(value);
    if (onSearch) {
      onSearch(value);
    }
  };

  return (
    <div className={`relative ${className}`}>
      <input
        type="text"
        value={query}
        onChange={handleChange}
        placeholder={placeholder}
        className={`pl-9 pr-4 py-1.5 border border-gray-200 rounded-lg focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-transparent text-sm ${inputClassName}`}
      />
      <BiSearch className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-500 text-base" />
    </div>
  );
}
