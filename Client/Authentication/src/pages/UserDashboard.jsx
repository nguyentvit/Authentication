import { useContext } from "react";
import { UserContext } from "../contexts/UserContext";

export default function UserDashboard() {
  const { user } = useContext(UserContext);
  return (
    <div>
      <h1>UserName: {user.userName} Id: {user.id}</h1>
      <p>Welcome to the user dashboard!</p>
    </div>
  );
}