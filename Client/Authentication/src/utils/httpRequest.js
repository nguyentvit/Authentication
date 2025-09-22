import axiosInstance from "../config/axiosConfig";

export const GET = async (url, config = {}) => {
  const response = await axiosInstance.get(url, config);
  return response.data;
};

export const POST = async (url, data = {}, config = {}) => {
  const response = await axiosInstance.post(url, data, config);
  return response.data;
};

export const PUT = async (path, body = {}, options = {}) => {
    const response = await axiosInstance.put(path, body, options);
    return response.data;
};

export const PATCH = async (path, body = {}, options = {}) => {
  const response = await axiosInstance.patch(path, body, options);
  return response.data;
};

export const DELETE = async (path, options = {}) => {
    const response = await axiosInstance.delete(path, options)
    return response.data
}

export default axiosInstance; 