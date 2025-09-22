import { GET, POST } from "../../utils/httpRequest";

export const deactiveUserService = async (id) => {
    try {
        const response = await POST(`admin/users/${id}/deactive`, {
            headers: {
                'Authorization': `Bearer ${localStorage.getItem('accessToken')}`
            }
        });
        return response;
    }
    catch (error) {
        throw error.response.data.detail;
    }
}

export const activeUserService = async (id) => {
    try {
        const response = await POST(`admin/users/${id}/active`, {
            headers: {
                'Authorization': `Bearer ${localStorage.getItem('accessToken')}`
            }
        });
        return response;
    }
    catch (error) {
        throw error.response.data.detail;
    }
}

export const getUserService = async () => {
    try {
        const response = await GET('users/info', {
            headers: {
                'Authorization': `Bearer ${localStorage.getItem('accessToken')}`
            }
        });
        console.log(response);
        return response;
    } catch (error) {
        throw error.response.detail;
    }
}