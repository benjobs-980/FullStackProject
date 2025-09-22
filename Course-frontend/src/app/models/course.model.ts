export class Course {
    id: number;
    title: string;
    shortDescription: string;
    longDescription: string;
    price: number;
    durationInHours: number;
    example: string;
    topics: string[];
    url?: string;
    slug: string; 

    constructor(
        id: number = 0,
        title: string = '',
        shortDescription: string = '',
        longDescription: string = '',
        price: number = 0,
        durationInHours: number = 0,
        example: string = '',
        topics: string[] = [],
        url?: string,
        slug: string = '' 
    ) {
        this.id = id;
        this.title = title;
        this.shortDescription = shortDescription;
        this.longDescription = longDescription;
        this.price = price;
        this.durationInHours = durationInHours;
        this.example = example;
        this.topics = topics;
        this.url = url;
        this.slug = slug; 
    }
}
