import { Dispatch, SetStateAction, useState } from 'react';
import { LeadsRequest } from '@generatedapi';

export interface UseLandingCtrlReturn {
  currentKey: string;
  state: LeadsRequest;
  handleChange: (value: any, name: string) => void;
  setState: Dispatch<SetStateAction<LeadsRequest>>;
}

export const useLandingCtrl = () => {
  const [state, setState] = useState<LeadsRequest>({
    fullName: '',
    phoneNumber: '',
    email: ''
  });
  const [currentKey, setCurrentKey] = useState<string>('');

  const handleChange = (value: any, name: string) => {
    setCurrentKey(name);
    setState((prev) => ({ ...(prev as any), [name]: value }));
  };

  return { state, setState, handleChange, currentKey } as UseLandingCtrlReturn;
};
