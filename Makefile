APP=main.fs

run:
    gforth $(APP)

docker-build:
    docker build -t forth-rpn-calc .

docker-run:
    docker run -it forth-rpn-calc

clean:
    rm -