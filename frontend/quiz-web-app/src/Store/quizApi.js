import { createApi, fetchBaseQuery } from "@reduxjs/toolkit/query/react";

export const quizApi = createApi({
    reducerPath: "quizApi",

    baseQuery: fetchBaseQuery({
        baseUrl: "https://localhost:44313/api/",
        prepareHeaders: (headers) => {
            const token = localStorage.getItem("auth");

            if (token) {
                headers.set("Authorization", `Bearer ${token}`);
            }

            return headers;
        }
    }),

    tagTypes: ["Quiz"],

    endpoints: (builder) => ({
        getQuizzes: builder.query({
            query: ({ offset, limit, filters }) => {
                const params = new URLSearchParams();

                params.append("offset", offset);
                params.append("limit", limit);

                if (filters?.keyword) {
                    params.append("keyword", filters.keyword);
                }

                if (filters?.difficulty) {
                    params.append(
                        "DifficultyLevel",
                        filters.difficulty
                    );
                }

                if (filters?.categoryId) {
                    params.append(
                        "categoryId",
                        filters.categoryId
                    );
                }

                return `quizzes?${params.toString()}`;
            },

            providesTags: ["Quiz"]
        }),

        deleteQuiz: builder.mutation({
            query: (quizId) => ({
                url: `quizzes/${quizId}`,
                method: "DELETE"
            }),

            invalidatesTags: ["Quiz"]
        })
    })
});

export const {
    useGetQuizzesQuery,
    useDeleteQuizMutation
} = quizApi;