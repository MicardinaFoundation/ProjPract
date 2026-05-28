import { useState } from "react";

export default () => {
    //const [options, setOptions] = useState<Category[]>(cathegoriesSource);
    const [options, setOptions] = useState<Company[]>([]);

    return { options, setOptions };
};