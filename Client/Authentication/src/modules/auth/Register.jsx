import React, { useState } from "react";
import { registerUserService } from "../../services/login";
import { useNavigate } from "react-router-dom";
import { UserContext } from "../../contexts/UserContext";

export default function Register() {
  const [formData, setFormData] = useState({
    username: "",
    password: "",
    isAdmin: true
  });

  const [errors, setErrors] = useState({
    username: "",
    password: "",
  });

  const [registerError, setregisterError] = useState("");
  const navigate = useNavigate();

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: value,
    }));
  };

  const validateForm = () => {
    let isValid = true;
    const newErrors = {
      username: "",
      password: "",
    };

    if (!formData.username.trim()) {
      newErrors.username = "Tên đăng nhập không được để trống";
      isValid = false;
    } else if (formData.username.length < 3) {
      newErrors.username = "Tên đăng nhập phải có ít nhất 3 ký tự";
      isValid = false;
    }

    if (!formData.password) {
      newErrors.password = "Mật khẩu không được để trống";
      isValid = false;
    } else if (formData.password.length < 6) {
      newErrors.password = "Mật khẩu phải có ít nhất 6 ký tự";
      isValid = false;
    }

    setErrors(newErrors);
    return isValid;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setregisterError("");
    if (validateForm()) {
      try {
        console.log(formData);
        const response = await registerUserService(
          formData.username,
          formData.password,
          formData.isAdmin
        );
        console.log(response);
        navigate("/");
      } catch (e) {
        console.log(e);
        setregisterError("Tài khoản hoặc mật khẩu không phù hợp");
      }
    }
  };

  return (
    <div className="flex justify-center items-center h-screen bg-gray-100">
      <div className="bg-white p-8 rounded-lg shadow-md w-96">
        <h1 className="text-2xl font-bold text-center mb-6">Đăng ký</h1>

        {registerError && (
          <div className="bg-red-100 border border-red-400 text-red-700 px-4 py-3 rounded relative mb-4">
            {registerError}
          </div>
        )}

        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <label className="block text-gray-700 mb-2">Tên đăng nhập</label>
            <input
              type="text"
              name="username"
              value={formData.username}
              onChange={handleChange}
              className="w-full px-4 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              required
            />
            {errors.username && (
              <p className="text-red-500 text-sm mt-1">{errors.username}</p>
            )}
          </div>

          <div>
            <label className="block text-gray-700 mb-2">Mật khẩu</label>
            <input
              type="password"
              name="password"
              value={formData.password}
              onChange={handleChange}
              className="w-full px-4 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
              required
            />
            {errors.password && (
              <p className="text-red-500 text-sm mt-1">{errors.password}</p>
            )}
          </div>
            <div>
  <label className="block text-gray-700 mb-2">Vai trò</label>
  <div className="flex space-x-4">
    <label className="flex items-center">
      <input
        type="radio"
        name="isAdmin"
        value="true"
        checked={formData.isAdmin === true}
        onChange={() => setFormData((prev) => ({ ...prev, isAdmin: true }))}
        className="mr-2"
      />
      Admin
    </label>
    <label className="flex items-center">
      <input
        type="radio"
        name="isAdmin"
        value="false"
        checked={formData.isAdmin === false}
        onChange={() => setFormData((prev) => ({ ...prev, isAdmin: false }))}
        className="mr-2"
      />
      User
    </label>
  </div>
</div>
          <button
            type="submit"
            className="w-full bg-blue-500 text-white py-2 rounded-md hover:bg-blue-600 transition-colors"
          >
            Đăng ký
          </button>
          <div className="text-center mt-4">
    <p className="text-sm text-gray-600">
      Chưa có tài khoản?{" "}
      <button
        type="button"
        onClick={() => navigate("/login")}
        className="text-blue-500 hover:underline"
      >
        Đăng nhập ngay
      </button>
    </p>
  </div>

        </form>
      </div>
    </div>
  );
}
