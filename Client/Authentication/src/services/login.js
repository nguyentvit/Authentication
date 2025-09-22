import { GET, POST } from "../utils/httpRequest";

export const loginService = async (userName, password) => {
    try {
        const response = await POST('identity/login', {
            userName,
            password
        });
        console.log(response);
        return response;
    } catch (err) {
        console.log(err);
        throw err;
    }
}

export const logOutService = async () => {
    try {
        await POST('identity/logout', {
            refreshToken: localStorage.getItem('refreshToken')
        });
    } catch (err) {
        console.log(err);
        throw err;
    }
}

export const refreshTokenService = async () => {
    try {
        const response = await POST('identity/refresh', {
            refreshToken: localStorage.getItem('refreshToken')
        });
        return response;
    } catch (err) {
        console.log(err);
        throw err;
    }
}

export const registerUserService = async (userName, passWord, isAdmin) => {
    try {
        const response = await POST('identity/register', {
            userName,
            passWord,
            isAdmin
        });
        return response;
    } catch (err) {
        console.log(err);
        throw err;
    }
    
}

