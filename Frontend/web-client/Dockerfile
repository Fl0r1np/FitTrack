# Stage 1: Build the Angular app
FROM node:22-alpine AS build
WORKDIR /app

# Copy package files and install dependencies
COPY package.json package-lock.json ./
RUN npm ci --legacy-peer-deps

# Copy the rest of the application and build for production
COPY . .
RUN npm run build -- --configuration production

# Stage 2: Serve the app with Nginx
FROM nginx:alpine

# Remove default nginx static assets
RUN rm -rf /usr/share/nginx/html/*

# Copy the Angular build output.
COPY --from=build /app/dist/web-client/browser /usr/share/nginx/html

# Add a configuration to Nginx to route all requests to index.html (required for Angular SPA routing)
RUN sed -i '10i\        try_files $uri $uri/ /index.html;' /etc/nginx/conf.d/default.conf

EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
