export class Course {
    id: number;
    title: string;
    description: string;
    price: number;
    durationInHours: number;

    constructor(id: number = 0, title: string = '',description: string = '', price: number = 0, durationInHours: number = 0){
        this.id = id,
        this.title = title,
        this.description = description,
        this.price = price,
        this.durationInHours = durationInHours
    }
}

