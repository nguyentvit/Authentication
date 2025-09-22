import { GET, POST } from "../../utils/httpRequest";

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