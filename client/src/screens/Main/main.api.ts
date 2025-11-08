import http from "@services/http";
import { SubjectValue } from "@screens/Main/Main.types.ts";

const postSubject = async (dto: SubjectValue) => {
  const response = await http.post("/subjects", dto);
  return response.data;
};

const putSubject = async (dto: SubjectValue) => {
  const response = await http.put("/subjects", dto);
  return response.data;
};

export const mainApi = {
  postSubject,
  putSubject,
};
